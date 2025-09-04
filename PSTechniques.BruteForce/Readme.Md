# Brute Force Problem Solving

Brute force is basically the "I'll try everything".

## When to use 
- **small Inputs:** If your problem has a tiny input space (e.g., `n < 20`), brute force is acceptable.
- **Baseline Testing:** It's useful for verifying the correctness of more optimized algorthms.
- **Simplicity:** When implementation speed matters more than efficiency.


## When Not to use 
- **Large Inputs:** When `n` is large, brute force explodes (exponential or factorial), making it impractical.
- **Real-Time Needs:** If you need near-instant results, brute force will get you nowhere
- **Better Alternatives Exist:** Always choose a smarter algorithm if available.

## Big O Analysis

- **Time Complexity:**
  -  Simple array iteration is `O(n)`.
  -  Dealing with subset `O(n²) `.
  -  Handling permutations `O(n!)`.
  -  Breaking early gives best-case `O(1)`.
  -  Breaking early gives worse-case `O(n)`.
  -  worse-case scenario is the one to look at.
  
- **Space Complexity:**
  -  Typically `O(1)` if no extra space is required.
  -  Input array is not counted.
  -  `O(n)` for storing Temp array.