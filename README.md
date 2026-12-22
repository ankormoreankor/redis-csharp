[![progress-banner](https://backend.codecrafters.io/progress/redis/d1198d2c-9a02-469d-9836-c648f5c71f2c)](https://app.codecrafters.io/users/ankormoreankor?r=2qF)

This is a starting point for C# solutions to the
["Build Your Own Redis" Challenge](https://codecrafters.io/challenges/redis).

In this challenge, you'll build a toy Redis clone that's capable of handling
basic commands like `PING`, `SET` and `GET`. Along the way we'll learn about
event loops, the Redis protocol and more.

**Note**: If you're viewing this repo on GitHub, head over to
[codecrafters.io](https://codecrafters.io) to try the challenge.

# Passing the first stage

The entry point for your Redis implementation is in `src/Program.cs`. Study and
uncomment the relevant code, then run the command below to execute the tests on
our servers:

```sh
codecrafters submit
```

That's all!

# Stage 2 & beyond

Note: This section is for stages 2 and beyond.

1. Ensure you have `dotnet (10.0)` installed locally
1. Run `./your_program.sh` to run your Redis server, which is implemented in
   `src/Program.cs`.
1. Run `codecrafters submit` to submit your solution to CodeCrafters. Test
   output will be streamed to your terminal.
