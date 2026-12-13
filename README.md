# Assignment 4 - C# (Functions, Enum and Struct)

## Code
All tasks are in `Assignment4_c#/Program.cs`. Each question is a separate method.

## How to run
Run the program, then type the task code you want to run, and `0` to exit:
- `F1` ... `F8`: Functions questions 1 to 8
- `E1` ... `E7`: Enum and Struct questions 1 to 7

## Functions

### Q1: Value type parameters, by value vs by reference
- **By value:** the function receives a **copy** of the value. Changing it inside the function does **not** change the original variable.
- **By reference (`ref`):** the function receives the **variable itself**. Changing it inside the function **does** change the original variable.
- Example (F1): `IncrementByValue(a)` leaves `a = 10`, while `IncrementByRef(ref b)` changes `b` from 10 to 11.

### Q2: Reference type parameters, by value vs by reference
- **By value:** the function receives a **copy of the reference**, so both point to the same object.
  - Changing the object's data (e.g. `student.Name = ...`) **is** visible to the caller.
  - Making the parameter point to a **new object** is **not** visible to the caller.
- **By reference (`ref`):** the function receives the caller's reference itself, so making it point to a new object **is** visible to the caller.
- Example (F2): `ModifyByValue` changes the name (caller sees it), `ReassignByValue` creates a new object (caller does not see it), `ReassignByRef` creates a new object (caller sees it).

### Notes
- Q3: the function has 4 parameters: two input numbers and two `out` parameters that return the sum and the difference.
- Q6: `MinMaxArray` returns the minimum and maximum through `ref` parameters.
- Q7: factorial is limited to 0 - 20 so the result fits in a `long`.

## Enum and Struct

### Notes
- Q3: season names are not case sensitive (e.g. `autumn` works).
- Q4: `Permissions` is a `[Flags]` enum, so permissions can be combined with `|`, removed with `& ~`, and checked with `&` or `HasFlag`.
- Q5: any color not in the `Colors` enum (Red, Green, Blue) is reported as "not a primary color".
- Q7: if two persons have the same oldest age, the first one entered is shown.