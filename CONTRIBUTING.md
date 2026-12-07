# Contributing

Changes from outside are welcome: a fix, a new color scheme, a spot worth diving into, or a clearer word.

## What helps most

- **A fix** for something that went wrong on your PC: a stutter, a black screen, a crash, a setting that didn't stick.
- **A new color scheme or spot.** Add it to `Presets.cs`, at the **end** of its list. The settings are saved by
  position, so adding in the middle would change what everyone already picked.
- **A report without a fix.** An issue that says what you ran, what you saw and what you expected is a contribution too.

## How to propose a change

1. **Small and clear** (a typo, a crash, a new palette): open a pull request against `main`.
2. **Anything that changes how it looks or runs for everyone** (the defaults, the shader, the timing): open an issue
   first and say what you want and why.
3. **Say how you checked it.** In the pull request, name your Windows version and graphics card, and what you saw.
   For a new palette or spot, a screenshot helps.

## The rules

- **Licence.** Contributions are made under the Apache License 2.0 (the LICENSE file), the same licence the code
  carries. By contributing you license your work under it.
- **Sign your commits.** Every commit needs a Developer Certificate of Origin sign-off, which says you wrote the
  change or otherwise have the right to submit it under the licence (DCO 1.1, developercertificate.org):

      Signed-off-by: Your Name <you@example.com>

  `git commit -s` adds the line for you.
