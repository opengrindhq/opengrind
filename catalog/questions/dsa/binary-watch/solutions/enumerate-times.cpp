#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> readBinaryWatch(int turnedOn) {
        auto ones = [](int x) {
            int count = 0;
            while (x > 0) {
                count += x & 1;
                x >>= 1;
            }
            return count;
        };
        vector<string> answer;
        for (int hour = 0; hour < 12; hour++) {
            for (int minute = 0; minute < 60; minute++) {
                if (ones(hour) + ones(minute) == turnedOn) {
                    string mm = to_string(minute);
                    if (minute < 10) mm = "0" + mm;
                    answer.push_back(to_string(hour) + ":" + mm);
                }
            }
        }
        return answer;
    }
};
