# ProgressiveBurnShader
[![Unity Version](https://img.shields.io/badge/Unity-6000.2.4f1%2B-blueviolet?logo=unity)](https://unity3d.com/get-unity/download)
[![Unity Pipeline Support (Built-In)](https://img.shields.io/badge/BiRP_❌-darkgreen?logo=unity)](https://unity3d.com/get-unity/download)
[![Unity Pipeline Support (URP)](https://img.shields.io/badge/URP_✔️-blue?logo=unity)](https://unity3d.com/get-unity/download)
[![Unity Pipeline Support (HDRP)](https://img.shields.io/badge/HDRP_❌-darkred?logo=unity)](https://unity3d.com/get-unity/download)

**ProgressiveBurnShader** is a versatile and highly customizable shader for Unity designed to implement realistic and dynamic progressive burning, melting, or dissolution effects on objects. It allows an object to gradually transition from its original state to a fully charred one, showcasing active burning in the intermediate phase and leaving behind **ash and cinders**.

![Shader gif](RepositoryData/BurningDemo.gif)

## Features

- **Progressive Burning:** Seamless transition between the following material states:
  - **Original Material:** The initial appearance of the object.
  - **Burning Material:** An active, dynamic destruction zone with intense glow, flames, or melting.
  - **Charred Material:** A state where the original material is charred but has not yet turned into ash. It may retain some of the original structure           but in a modified, blackened form.
  - **Cooled Material (Ash/Cinders):** The final state of the material, represented by the ash and cinders remaining after burning.

- **Flexible Progress Control:**
  - **Burn Progress:** Allows control over the "leading edge" of the burn wave, determining which part of the object has actively started to deteriorate.
  - **Cooling Progress:** Manages the "trailing edge" of the wave, defining which part of the object has fully cooled down and turned into ash/cinders. This enables precise tuning of the active burn zone's width.

- **Customizable Transitions:**
  - **Transition Width:** Allows precise setting of the gradient's width for smooth transitions between different material states.
  - **Transition Shape:** Controls the curve of the gradient, creating both sharp and soft, organic transition edges for a more natural look.

- **Organic Deterioration:**
  - Utilizes **detailed 3D noise** to create organic, uneven, "ragged" burn and ash edges, avoiding unnatural perfect shapes.
  - **Noise Animation:** Allows animating the noise, bringing the effect to life with dynamic flames, smoldering, or melting material.

- **Flexible Burn Direction:**
  - Ability to choose whether the burn spreads relative to the **object's local axes** (the effect moves with the object as it rotates) or **world axes** (the effect always spreads in a specific world direction, regardless of object rotation).
  - **Axis Configuration:** Allows selecting the axis (X, Y, Z) and direction (positive/negative) of the fire spread.

- **Full PBR Compatibility:** The shader supports all necessary texture maps for each of the three material states, ensuring photorealistic lighting and interaction with the environment.

## Shader Variants

The project includes four main shader variants for different needs:

1.  **`ProgressiveBurnProcedural`**: The burning effect on the charred part glows using Voronoi noise. Ash is generated procedurally using Simplex Noise.
2.  **`ProgressiveBurnProceduralAutoCooling`**: Similar to `ProgressiveBurnProcedural`, but **the cooling of the charred part and ash coverage occur automatically**, following the overall burn progress parameter (`BurnAmount`). The exact timing and speed of cooling and ash appearance are **flexibly configurable** via material parameters.
![ProceduralShader](RepositoryData/ProceduralShader.png)
4.  **`ProgressiveBurnTextured`**: The burning effect on the charred part glows using a provided texture. Ash is also represented by a texture, allowing the use of pre-made PBR ash materials.
5.  **`ProgressiveBurnTexturedAutoCooling`**: Similar to `ProgressiveBurnTextured`, but with **automatic, configurable cooling of the charred part and ash coverage**.
![TexturedShader](RepositoryData/TexturedShader.png)

## Usage

Due to the **highly flexible configuration** of various material layers and effects, this shader might seem complex at first glance. To understand and achieve desired results, it is highly recommended to:

1.  **Study the provided demo scenes.** They showcase various configurations and capabilities of the shader.
2.  **Experiment with material parameters.** Changing each parameter helps understand its impact on the final effect.

### **Important Note: `ProgressiveBurnParameterSetter` Script**

If you plan to use **locally-oriented burn direction (`_UseWorldSpace` disabled)** and your object can move or rotate, you must attach the **`ProgressiveBurnParameterSetter` script** to the game object using the shader material. This script automatically updates necessary shader parameters to ensure the burn effect correctly tracks the object in its local space.

## INSTALLATION
Import [ProgressiveBurnShader.unitypackage](https://github.com/dimdimich123/ProgressiveBurnShader/releases) via *Assets-Import Package*