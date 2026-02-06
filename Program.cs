﻿using Application;
using Core;
using System;

// Instanciamos el servicio de la capa de Aplicación
var appService = new ApplicationService();

Console.WriteLine(appService.GetCombinedMessage());

Console.WriteLine("\n--- Lista de Películas ---");
foreach (var pelicula in appService.GetAllPeliculas())
{
    Console.WriteLine($"Título: {pelicula.Nombre} | Año: {pelicula.AnioEstreno} | Género: {pelicula.Tipo}");
}

Console.WriteLine("\n--- Actores en Películas de Terror ---");
foreach (var actor in appService.GetActoresEnPeliculasDeTerror())
{
    Console.WriteLine($"Actor: {actor.Nombre} ({actor.Pais})");
}
