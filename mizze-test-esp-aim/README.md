# Mizze Test ESP/AIM — actualización nuevo juego (OB56)

Parche `Assembly-CSharp` mínimo (IFix) para probar la versión nueva del juego:
solo dibujo en pantalla con ESP + aimbot, sin tocar el binario del juego.

## Archivos

| Archivo | Qué es |
|---|---|
| `bundles/v5-texto.assembly-csharp-patch.JF52Gn~2BbhBWv~2Fa2UgRmQ~2FBprUkA~3D` | Bundle de prueba: solo texto “TEST v5 OK” (caja roja + texto con estilo propio) |
| `bundles/v1-esp-aim.assembly-csharp-patch.JF52Gn~2BbhBWv~2Fa2UgRmQ~2FBprUkA~3D` | Bundle ESP + aimbot |
| `bundles/Assembly-CSharp-patch-v5.bytes` | Script IFix v5 (3.447 bytes) |
| `bundles/Assembly-CSharp-patch-v1.bytes` | Script IFix v1 ESP/AIM (9.762 bytes) |
| `source/TestOnly.cs` | v5: OnGUI con GUIStyle + DrawTexture |
| `source/EspAimTest.cs` | v1: ESP (caja/nombre/HP) + aim al disparar |
| `source/GameBindings.cs` | Declaraciones actualizadas a la versión nueva |
| `source/CompilerHost.cs` | Config de fixes (+ `GCommon.ResHotUpdater.FinalHash`) |
| `patched-framework/` | Evidencia del gate `TestCodePatch` (alternativa con framework parcheado) |

## Instalación (en el iPhone)

1. Haz respaldo del archivo actual en:
   `Documents/contentcache/Compulsory/ios/gameassetbundles/codepatch/`
2. Reemplaza el archivo de esa carpeta por el bundle v5, **con el nombre exacto**:
   `assembly-csharp-patch.JF52Gn~2BbhBWv~2Fa2UgRmQ~2FBprUkA~3D`
   (al descargar del repo, quítale el prefijo `v5-texto.` / `v1-esp-aim.` al nombre del archivo).
3. Abre el juego: en el lobby debe verse **“TEST v5 OK”** (caja roja arriba al centro).
4. Si se ve, cambia al bundle v1: en partida verás cajas rojas con nombre/HP y el aim actúa al disparar. Toca arriba a la izquierda para activar/desactivar ESP/AIM.

## Cambios de la actualización (mapeo viejo → nuevo)

- `CGKJLKPMGDJ → JNHPMNJDKEN` (campos de mira remapeados por posición)
- `JMAGGLCNGIG → HGLGCJPLLHH`, método `ILPNGCMEFFI → ICECFHAFBJC`
- `Player.FDMIEDDNCEC → Player.AHIECPJOJOL`
- `LKOOALMKJND → EPKKBKAKNIP`
- `HBIBDMMOOOK → LLKBKJNHFAO`, `CFCAIHEGCJP → AODNHLEDDMK`
- Fixes nuevos: `GCommon.ResHotUpdater.FinalHash` + `SceneEditBoxSelectTool.OnGUI`

## Build (en PC, con el BuildKit de Mizze)

En una copia del kit: `GameBindings.cs` = el de `source/`, producción = solo
`GameBindings.cs` + `TestOnly.cs` (o `EspAimTest.cs`), y en `CompilerHost.cs`
agregar el fix `FinalHash`. Luego:

```
node menu/source/build.cjs <toolchain>
node menu/source/package.cjs
```

El bundle UnityFS se arma con cabecera del bundle original (flags `0x243`,
blocksInfo LZ4HC, datos sin comprimir, CAB `CAB-fb083c06d442e25cd401db5b071fbaea`).

## Alternativa: framework parcheado

Si el bundle no se carga, la otra vía de Mizze es parchear el gate
`COW.GameConfig.get_TestCodePatch` en el UnityFramework (nueva RVA `0x54D0134`:
`fd7bbfa9fd030091` → `20008052c0035fd6`) y poner el `.bytes` en la carpeta
CodePatch. Detalles en `patched-framework/README-framework.txt`.
