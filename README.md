# global-metadata.dat string editor

for android games exported with the unity il2cpp scripting backend, the strings used in code get compiled into `assets\bin\Data\Managed\Metadata\global-metadata.dat`. this is a small tool to edit those strings, written as part of a localization workflow.

## reference

- [il2cppdumper](https://github.com/Perfare/Il2CppDumper)
  everything i know about the format of this file comes from reading that tool's source. it dumps class definitions from the compiled libil2cpp.so and global-metadata.dat, in forms usable by ida rename scripts, uabe and assetstudio dlls.

## how editing works

in global-metadata.dat the strings are stored as a list in the header holding the offset, length and so on of each string, followed by a data region where all strings are packed back to back. since the list has the lengths, no trailing \0 is needed.

the number of strings never changes, so the list is overwritten in place. the data region can change size: if the edited data fits in the original length it is written over the original, and if it is longer it is written to the end of the file.
