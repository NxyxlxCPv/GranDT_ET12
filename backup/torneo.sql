-- MySQL dump 10.13  Distrib 8.0.46, for Win64 (x86_64)
--
-- Host: 127.0.0.1    Database: GranDT_ET12
-- ------------------------------------------------------
-- Server version	8.0.46

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Dumping data for table `detalleplantilla`
--

LOCK TABLES `detalleplantilla` WRITE;
/*!40000 ALTER TABLE `detalleplantilla` DISABLE KEYS */;
/*!40000 ALTER TABLE `detalleplantilla` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping data for table `equipo`
--

LOCK TABLES `equipo` WRITE;
/*!40000 ALTER TABLE `equipo` DISABLE KEYS */;
INSERT INTO `equipo` VALUES (2,'Boca Juniors'),(5,'Club Atlético Platense'),(3,'Independiente'),(4,'Racing Club'),(1,'River Plate');
/*!40000 ALTER TABLE `equipo` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping data for table `futbolista`
--

LOCK TABLES `futbolista` WRITE;
/*!40000 ALTER TABLE `futbolista` DISABLE KEYS */;
INSERT INTO `futbolista` VALUES (1,'Franco','Armani','El Pulpo','1986-10-16','Arquero',15000000.00,1),(2,'Jeremías','Ledesma','Conan','1993-02-13','Arquero',12000000.00,1),(3,'Paulo','Díaz','Paulo','1994-08-25','Defensor',25000000.00,1),(4,'Germán','Pezzella','El Bahiense','1991-06-27','Defensor',20000000.00,1),(5,'Marcos','Acuña','El Huevo','1991-10-28','Defensor',22000000.00,1),(6,'Fabricio','Bustos','El Tractor','1996-04-28','Defensor',18000000.00,1),(7,'Enzo','Díaz','Enzo','1995-09-24','Defensor',16000000.00,1),(8,'Enzo','Pérez','Enzo','1986-02-22','Mediocampista',14000000.00,1),(9,'Rodrigo','Aliendro','Peti','1991-02-16','Mediocampista',15000000.00,1),(10,'Manuel','Lanzini','Manu','1993-02-15','Mediocampista',20000000.00,1),(11,'Ignacio','Fernández','Nacho','1990-01-12','Mediocampista',18000000.00,1),(12,'Claudio','Echeverri','El Diablito','2006-01-02','Mediocampista',30000000.00,1),(13,'Facundo','Colidio','Facu','2000-01-04','Delantero',22000000.00,1),(14,'Miguel','Borja','El Colibrí','1993-01-26','Delantero',28000000.00,1),(15,'Pablo','Solari','Pablito','2001-03-22','Delantero',20000000.00,1),(16,'Sergio','Romero','Chiquito','1987-02-22','Arquero',14000000.00,2),(17,'Leandro','Brey','Lea','2002-09-21','Arquero',10000000.00,2),(18,'Marcos','Rojo','Marquitos','1990-03-20','Defensor',18000000.00,2),(19,'Nicolás','Figal','Nico','1994-04-03','Defensor',16000000.00,2),(20,'Luis','Advíncula','El Rayo','1990-03-02','Defensor',17000000.00,2),(21,'Lautaro','Blanco','Lauti','1999-02-19','Defensor',19000000.00,2),(22,'Aaron','Anselmino','Aaron','2005-04-29','Defensor',25000000.00,2),(23,'Pol','Fernández','Pol','1991-10-11','Mediocampista',15000000.00,2),(24,'Cristian','Medina','Maravilla','2002-06-01','Mediocampista',26000000.00,2),(25,'Kevin','Zenón','Kevin','2001-07-30','Mediocampista',25000000.00,2),(26,'Ignacio','Miramón','Nacho','2003-06-12','Mediocampista',16000000.00,2),(27,'Edinson','Cavani','El Matador','1987-02-14','Delantero',35000000.00,2),(28,'Miguel','Merentiel','La Bestia','1996-02-24','Delantero',30000000.00,2),(29,'Exequiel','Zeballos','El Changuito','2002-04-24','Delantero',20000000.00,2),(30,'Milton','Giménez','Milton','1996-08-12','Delantero',18000000.00,2),(31,'Rodrigo','Rey','Rey','1991-03-08','Arquero',16000000.00,3),(32,'Diego','Segovia','Diego','2000-05-15','Arquero',8000000.00,3),(33,'Joaquín','Laso','Laso','1990-07-04','Defensor',12000000.00,3),(34,'Kevin','Lomónaco','Kevin','2002-01-08','Defensor',18000000.00,3),(35,'Federico','Vera','Fede','1998-03-24','Defensor',14000000.00,3),(36,'Damián','Pérez','Damián','1988-12-22','Defensor',10000000.00,3),(37,'Ivan','Marcone','El Capo','1990-06-03','Mediocampista',15000000.00,3),(38,'Lucas','González','Saltita','2000-06-03','Mediocampista',14000000.00,3),(39,'Felipe','Loyola','Pipe','2000-11-09','Mediocampista',18000000.00,3),(40,'Federico','Mancuello','Mancu','1989-03-26','Mediocampista',12000000.00,3),(41,'Gabriel','Ávalos','El Tanque','1990-10-12','Delantero',20000000.00,3),(42,'Santiago','Hidalgo','Santi','2005-02-17','Delantero',15000000.00,3),(43,'Alexis','Canelo','Canelo','1992-02-03','Delantero',14000000.00,3),(44,'Matías','Giménez','Mati','1999-03-06','Delantero',16000000.00,3),(45,'Gabriel','Arias','Gabi','1987-09-13','Arquero',15000000.00,4),(46,'Facundo','Cambeses','Facu','1997-04-09','Arquero',11000000.00,4),(47,'Leonardo','Sigali','El Oso','1987-05-29','Defensor',12000000.00,4),(48,'Agustín','García Basso','Agus','1992-04-25','Defensor',17000000.00,4),(49,'Marco','Di Cesare','Marco','2002-01-30','Defensor',20000000.00,4),(50,'Gastón','Martirena','Gasti','2000-01-05','Defensor',18000000.00,4),(51,'Gabriel','Rojas','Gabi','1997-06-22','Defensor',16000000.00,4),(52,'Bruno','Zuculini','Zucu','1993-04-02','Mediocampista',15000000.00,4),(53,'Juan Fernando','Quintero','Juanfer','1993-01-18','Mediocampista',25000000.00,4),(54,'Agustín','Almendra','Agus','2000-02-11','Mediocampista',18000000.00,4),(55,'Santiago','Sosa','Santi','1999-05-03','Mediocampista',22000000.00,4),(56,'Adrian','Martínez','Maravilla','1992-07-07','Delantero',28000000.00,4),(57,'Roger','Martínez','Roger','1994-06-23','Delantero',24000000.00,4),(58,'Luciano','Vietto','Lucho','1993-12-05','Delantero',20000000.00,4),(59,'Johan','Carbonero','Johan','1999-07-20','Delantero',19000000.00,4),(60,'Juan Pablo','Cozzani','Juampi','1998-05-09','Arquero',12000000.00,5),(61,'Joaquín','Blázquez','Joaco','2001-01-28','Arquero',9000000.00,5),(62,'Gastón','Suso','Gaston','1991-03-12','Defensor',13000000.00,5),(63,'Ignacio','Vázquez','Nacho','1997-06-15','Defensor',14000000.00,5),(64,'Sasha','Marcich','Sasha','1998-05-29','Defensor',12000000.00,5),(65,'Bautista','Barros Schelotto','Bauti','2000-01-13','Defensor',13000000.00,5),(66,'Carlos','Villalba','Carlitos','1998-07-19','Mediocampista',14000000.00,5),(67,'Fernando','Juárez','Ajito','1998-08-23','Mediocampista',12000000.00,5),(68,'Leonel','Picco','Leo','1998-10-22','Mediocampista',15000000.00,5),(69,'Franco','Mineria','Franco','2002-11-04','Mediocampista',11000000.00,5),(70,'Mateo','Pellegrino','Flaco','2001-10-22','Delantero',18000000.00,5),(71,'Ronaldo','Martínez','Roni','1996-04-25','Delantero',15000000.00,5),(72,'Augusto','Lotti','Lotti','1996-06-10','Delantero',16000000.00,5),(73,'Ignacio','Schor','El Pájaro','2000-08-04','Delantero',14000000.00,5);
/*!40000 ALTER TABLE `futbolista` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping data for table `plantilla`
--

LOCK TABLES `plantilla` WRITE;
/*!40000 ALTER TABLE `plantilla` DISABLE KEYS */;
/*!40000 ALTER TABLE `plantilla` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping data for table `puntuacionfecha`
--

LOCK TABLES `puntuacionfecha` WRITE;
/*!40000 ALTER TABLE `puntuacionfecha` DISABLE KEYS */;
/*!40000 ALTER TABLE `puntuacionfecha` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping data for table `usuario`
--

LOCK TABLES `usuario` WRITE;
/*!40000 ALTER TABLE `usuario` DISABLE KEYS */;
INSERT INTO `usuario` VALUES (1,'Ruth','Lezcano','ruthlezcano.et12d1@email.com','2008-01-18','5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',1);
/*!40000 ALTER TABLE `usuario` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-11-30 10:48:31
