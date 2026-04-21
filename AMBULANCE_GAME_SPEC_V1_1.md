# 🚑 Ambulance Rescue Game – SPEC V1.1 (Unity 2D)

## 🎯 Goal
Player rescues soldiers by staying inside their trigger for 3 seconds.

---

## 🗺 Map
- Size: 18x18 units
- Spawn range: X [-9, 9], Y [-9, 9]
- Map has boundaries (player cannot leave)

---

## 🎮 Entities

### Player
- Shape: circle
- Scale: (0.2, 0.2)
- Moves via mouse click
- Has Collider2D + Rigidbody2D

---

### Soldier
- Shape: circle
- Scale: (0.2, 0.2)
- Trigger collider scale: (0.24, 0.24)
- Destroyed when:
  - rescued
  - lifetime expired

---

## 🧠 Core Mechanics

### Rescue
- Player must stay inside trigger for 3 seconds
- If player leaves → reset progress

---

### Lifetime
- Each soldier lives for 8–9 seconds

---

### Spawn
- Spawn interval: 2.8 seconds
- Max alive: 4
- Spawn randomly within map

---

## 🎯 Game Rules
- Duration: 60 seconds
- Lose if 3 soldiers die
- Win if timer reaches 0

---

## 📊 UI (ALREADY IMPLEMENTED)
Display:
- Rescued count
- Dead count
- Remaining time

AI should UPDATE these values, NOT recreate UI.

---

## 🔁 Flow

1. Spawn soldier
2. Player moves to soldier
3. Enter trigger
4. Stay 3 seconds → rescued
5. OR timeout → dead

---

## 🧩 Components

### GameManager
- Tracks time, rescued, dead
- Updates UI
- Handles win/lose

---

### Soldier
- Handles:
  - lifetime countdown
  - trigger detection
  - rescue timer
- Sends result to GameManager

---

### Spawner
- Spawns soldier within bounds
- Respects maxAlive
- Fixed spawn interval

---

## ⚙️ Constraints

- Use Time.deltaTime
- Use OnTriggerEnter2D / Exit
- Do NOT use Update-heavy FindObjectOfType
- Cache GameManager reference

---

## 🧪 Expected Feel

- Player can realistically rescue ~10–12 soldiers
- Some soldiers will die if player is inefficient
- Game should feel slightly tense but fair

---

## ❌ Not Required

- No difficulty scaling
- No spawn distance constraint
- No effects

---

## 💡 AI Guidelines

- Keep logic simple and readable
- Avoid unnecessary abstraction
- Use serialized fields for tuning

## 🧠 Architecture Guidelines

- Prefer composition over inheritance
- Avoid tight coupling between classes
- Use events or callbacks for communication
- Each class should have a single responsibility