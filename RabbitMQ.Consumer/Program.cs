//BAĞLANTI OLUŞTURMA

using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

ConnectionFactory factory = new ConnectionFactory();
factory.Uri = new Uri("amqps://krhetdfy:TekZUcsOZGS0-RdCUh9kwGHSwLLGyoCJ@beaver.rmq.cloudamqp.com/krhetdfy");


//BAĞLANTIYI AKTİFLEŞTİRME VE KANAL AÇMA

using IConnection connection = factory.CreateConnection();
using IModel channel = connection.CreateModel();

#region Basit Düzeyde RabbitMQ Kullanımı

////QUEUE OLUŞTURMA

//channel.QueueDeclare(queue: "example-queue", exclusive: false,durable:true);


////QUEUE'DAN MESAJ OKUMA

//EventingBasicConsumer consumer = new(channel);
//channel.BasicConsume(queue: "example-queue", autoAck: false, consumer: consumer);
//channel.BasicQos(0, 1, false);
//consumer.Received += (sender, e) =>
//{


//    //KUYRUĞA GELEN MESAJLARIN İŞLENDİĞİ YERDİR
//    //e.Body : KUYRUKTAKİ MESAJIN VERİSİNİ BÜTÜNSEL OLARAK GETİRECEKTİR
//    //e.Body.Span yada e.Body.ToArray() : KUYRUKTAKİ MESAJIN BYTE VERİSİNİ GETİRECEKTİR


//    Console.WriteLine(Encoding.UTF8.GetString(e.Body.Span));
//    channel.BasicAck(deliveryTag: e.DeliveryTag, multiple: false); // KUYRUĞA MESAJI SİLMESİ İÇİN ONAY VERİLİYOR.
//};

#endregion


#region Direct Exchange Davranışı

// PUBLİSHER SADECE TEK BİR ROUTING_KEY' E VERİ YAYINLAR. YANİ O ROUTING_KEY'E SAHIP OLAN KUYRUĞA. 
//channel.ExchangeDeclare(exchange: "direct-exchange-example", type: ExchangeType.Direct);

//string queueName = channel.QueueDeclare().QueueName;

//channel.QueueBind(queue: queueName, exchange: "direct-exchange-example", routingKey: "direct-queue-example");


//EventingBasicConsumer consumer = new(channel);
//channel.BasicConsume(queue: queueName, autoAck: true, consumer: consumer);

//consumer.Received += (sender, e) =>
//{

//    Console.WriteLine(Encoding.UTF8.GetString(e.Body.Span));

//};
#endregion



#region Fanout Exchange Davranışı

//// İLGİLİ EXCHANGE' E BIND OLMUŞ TÜM KUYRUKLARA MESAJI GÖNDERECEKTİR. YAPISI GEREĞİ ROUNTING_KEY'E GEREK YOKTUR. KUYRUĞUN MESAJI ALABİLMESİ İÇİN O EXCHANGE'E BIND OLMASI YETERLİDİR.

//channel.ExchangeDeclare(exchange: "fanout-exchange-example", type: ExchangeType.Fanout);

//Console.Write("Kuyruk adını giriniz : ");
//string queueName = Console.ReadLine();

//channel.QueueDeclare(queue:queueName,exclusive:false);

//channel.QueueBind(queue: queueName, exchange: "fanout-exchange-example", routingKey: string.Empty);


//EventingBasicConsumer consumer = new(channel);
//channel.BasicConsume(queue: queueName, autoAck: true, consumer: consumer);

//consumer.Received += (sender, e) =>
//{

//    Console.WriteLine(Encoding.UTF8.GetString(e.Body.Span));

//};
#endregion

#region Topic Exchange Davranışı

// ROUTING_KEY'LERI KULLANARAK MESAJLARI KUYRUKLARA YÖNLENDİRMEK İÇİN KULLANILAN EXCHANGE TÜRÜDÜR. BU EXCHANGE İLE ROUTING_KEYLERİN BİR KISMINA/FORMATINA/YAPISINA/YAPISINDAKİ KEYLERE GÖRE KUYRUKLARA MESAJ GÖNDERİLİR.
// KUYRUKLAR DA ROUNTING_KEY'E GÖRE BU EXCHANGE'E ABONE OLABİLİR VE SADECE İLGİLİ ROUTING_KEY' E GÖRE GÖNDERİLEN MESAJLARI ALABİLİRLER. 


channel.ExchangeDeclare(exchange: "topic-exchange-example", type: ExchangeType.Topic);

Console.Write("Dinlenecek topic formatını giriniz : ");
string topic = Console.ReadLine();

string queueName = channel.QueueDeclare().QueueName;

channel.QueueBind(queue: queueName, exchange: "topic-exchange-example", routingKey: topic);


EventingBasicConsumer consumer = new(channel);
channel.BasicConsume(queue: queueName, autoAck: true, consumer: consumer);

consumer.Received += (sender, e) =>
{

    Console.WriteLine(Encoding.UTF8.GetString(e.Body.Span));

};
#endregion


Console.Read();