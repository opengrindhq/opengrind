#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minNumberOfFrogs(string croak_of_frogs) {
        const string letters = "croak";
        // open_calls[s] is how many frogs have printed letter s and are waiting for letter s + 1.
        int open_calls[4] = {0, 0, 0, 0};
        int total = 0;
        int busiest = 0;
        for (char ch : croak_of_frogs) {
            int s = (int)letters.find(ch);
            if (s == 0) {
                open_calls[0]++;
                total++;
            } else {
                int waiting = open_calls[s - 1];
                if (waiting == 0) return -1;
                open_calls[s - 1]--;
                if (s < 4) open_calls[s]++;
                else total--;
            }
            busiest = max(busiest, total);
        }
        return total == 0 ? busiest : -1;
    }
};
