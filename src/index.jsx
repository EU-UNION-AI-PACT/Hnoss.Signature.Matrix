// ✓ BREAKPOINT 21:16 - Working version with fixes
// - Tailwind CSS scrollbar fix (no bg-primary/50 error)
// - SignatureCanvas with Undo/Redo functionality
// - Email service prepared (commented out for now)
// - Vite cache cleared and running stable

import React from "react";
import { createRoot } from "react-dom/client";
import App from "./App";
import "./styles/tailwind.css";
import "./styles/index.css";

const container = document.getElementById("root");
const root = createRoot(container);

root.render(<App />);
