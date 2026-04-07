{pkgs ? import <nixpkgs> {}}: let
in
  pkgs.mkShell {
    buildInputs = with pkgs; [
      alejandra
      dotnet-sdk_10
      dotnet-ef
    ];
  }
