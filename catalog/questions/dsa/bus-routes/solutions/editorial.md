## Scan every bus each round

Start from the source. Each round rides every bus that serves a stop reached so far, and the new stops those buses reach become the starting stops for the next round. The round number is the number of rides. Every round looks at every bus, so the time is O(R × L), with R buses and L stops in total. The space is O(L).

## Link buses by testing every pair

Test every pair of buses for a shared stop. Then run a search over buses, starting from the ones that serve the source. Each pair test costs about the number of stops on a bus, so the time is O(R² × S), where S is a typical bus's stop count. The sets of stops dominate the memory, so the space is O(L).

## Index buses by stop (optimal)

Map each stop to the buses that serve it. The buses at the source each cost one ride, and they go in the queue first. Board a bus and walk its stops. The first time a stop appears, every bus that serves it is queued with one more ride. A stop is handled once, so each bus is queued at most once. The first bus that serves the target answers the question. The time is O(L), and the space is O(L).

## Walk through example 1

Take the routes `[2, 4, 8]`, `[8, 10]`, `[4, 6, 10]` and `[1, 3]`, from stop 2 to stop 10. Bus 0 serves the source, so it costs one ride. Its stop 4 brings in bus 2 at two rides, and its stop 8 brings in bus 1, also at two rides. Bus 2 is first in the queue, and it serves stop 10, the target. The answer is 2.
