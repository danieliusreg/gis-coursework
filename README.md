# GIS coursework — selected source code

University assignments in geographic information systems, completed with AI-assisted development and debugging. This is a selected source-code collection, not the complete original Unity project.

## Assignments
- **01 — ArcGIS maps:** interactive 2D and 3D maps, city layers, map controls, search and spatial buffers.
- **02 — City analysis:** filtering, clustering, distance measurement and PNG map export.
- **03 — Unity ArcGIS:** C# scripts for WASD movement, raycast-based point collection and score tracking.

## Running
For assignments 01 and 02, run `python -m http.server 8000` from this directory and open the HTML files through localhost. Internet access and the external ArcGIS services are required. Service access, availability and applicable terms may change.

Assignment 03 contains scripts only. To reconstruct the exercise, install Unity 6000.0.85f2, ArcGIS Maps SDK for Unity 2.4.0, Unity Input System and TextMesh Pro. Set up an ArcGIS map and camera, attach KamerosValdymas to the object with ArcGISLocationComponent, attach TaskoSurinkimas to collectible objects with colliders, and assign a TMP text field to ZaidimoValdymas. Configure your own ArcGIS credentials locally; never commit them. No complete scene, SDK package or third-party assets are included.

## Attribution and limitations
ArcGIS, Unity and their respective libraries and services belong to their owners. No ownership of third-party resources is claimed. Original coursework logic is retained. The selected files have been inspected for obvious embedded credentials but this is not a comprehensive security audit. Runtime behavior has not been verified in this extracted version. Publication remains subject to university coursework rules and applicable third-party terms.
