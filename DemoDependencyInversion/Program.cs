using DemoDependencyInversion;

IServicioMusica miServicio1 = new ServicioStreaming();
Reproductor miReproductor1 = new Reproductor(miServicio1);
miReproductor1.Sonar("Favorite");

Console.WriteLine("-----------------------------------");

IServicioMusica miServicio2 = new ServicioLocal();
Reproductor miReproductor2 = new Reproductor(miServicio2);
miReproductor2.Sonar("Favorite.MP3");