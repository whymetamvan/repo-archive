POR QUE NO SE VEIA NADA
El menu de Mizze no se carga solo: hay que forzar GameConfig.get_TestCodePatch()=true
parcheando el UnityFramework del juego (asi se hacia antes, ver menu/source/loader-evidence.json).
Con la actualizacion la RVA cambio de 0x507c3e0 a 0x54D0134, asi que el gate nunca se abria
y el juego ignoraba el .bytes de tu carpeta.

QUE HAY AQUI
UnityFramework (207332896 bytes) = el de FF_1.35.1_OB56.ipa con 8 bytes cambiados en 0x54D0134:
  antes: fd 7b bf a9 fd 03 00 91   (stp x29,x30,[sp,#-16]! ; mov x29,sp)
  ahora: 20 00 80 52 c0 03 5f d6   (mov w0,#1 ; ret)
SHA256: 0de16f14ccb91d1667d3569f8644ce0229daca434f724ff344d38c89761eb27b

PASOS
1. Reemplaza Frameworks/UnityFramework.framework/UnityFramework dentro del IPA del MISMO
   build que tienes instalado (este parche viene del IPA OB56 1.35.1 de tu carpeta Downloads;
   si tu juego instalado es otro build, hay que parchear ese UnityFramework en la misma RVA
   relativa de su dump).
2. Re-firma e instala como siempre.
3. Pon Assembly-CSharp-patch.bytes en la misma carpeta CodePatch de antes.
   Prueba primero la v2 (texto TEST v2 OK, sin tocar nada del juego):
   exports\Mizze-Test-v2-GUI-20261227-001418\Assembly-CSharp-patch.bytes
4. Si se ve el texto, cambia el .bytes por la v1 ESP/AIM:
   exports\Mizze-Test-ESP-AIM-20261227-000311\Assembly-CSharp-patch.bytes
   (en partida: cajas rojas + nombre/HP; aim al disparar).
