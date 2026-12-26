#include <string>
#include <vector>

using namespace std;

class Solution {
public:
    char slowestKey(vector<int>& release_times, string keys_pressed) {
        char best_key = keys_pressed[0];
        int max_duration = release_times[0];
        for (size_t i = 1; i < release_times.size(); ++i) {
            int start = release_times[i - 1];
            int dur = release_times[i] - start;
            char ch = keys_pressed[i];
            if (dur > max_duration || (dur == max_duration && ch > best_key)) {
                max_duration = dur;
                best_key = ch;
            }
        }
        return best_key;
    }
};
