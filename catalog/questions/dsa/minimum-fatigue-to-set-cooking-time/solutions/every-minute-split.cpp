using namespace std;

class Solution {
public:
    int minFatigueToSetTime(int startAt, int moveCost, int pushCost, int targetSeconds) {
        long long best = -1;
        for (int minutes = 0; minutes < 100; minutes++) {
            int seconds = targetSeconds - 60 * minutes;
            if (seconds < 0 || seconds > 99) continue;
            int digits[4] = {minutes / 10, minutes % 10, seconds / 10, seconds % 10};
            // Leading zeros only add presses, so the press list starts at its first non-zero digit.
            int first = 0;
            while (first < 3 && digits[first] == 0) first++;
            int finger = startAt;
            long long cost = 0;
            for (int i = first; i < 4; i++) {
                int key = digits[i];
                int move = key == finger ? 0 : moveCost;
                int spent = move + pushCost;
                cost += spent;
                finger = key;
            }
            if (best < 0 || cost < best) best = cost;
        }
        return (int)best;
    }
};
