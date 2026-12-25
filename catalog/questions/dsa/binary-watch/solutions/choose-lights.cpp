#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
    vector<pair<char, int>> lights;
    vector<string> answer;

    void choose(int start, int left, int hour, int minute) {
        if (left == 0) {
            if (hour < 12 && minute < 60) {
                string mm = to_string(minute);
                if (minute < 10) mm = "0" + mm;
                answer.push_back(to_string(hour) + ":" + mm);
            }
            return;
        }
        for (int i = start; i < (int)lights.size(); i++) {
            char kind = lights[i].first;
            int value = lights[i].second;
            if (kind == 'h') {
                choose(i + 1, left - 1, hour + value, minute);
            } else {
                choose(i + 1, left - 1, hour, minute + value);
            }
        }
    }

public:
    vector<string> readBinaryWatch(int turnedOn) {
        lights.clear();
        answer.clear();
        for (int value : {1, 2, 4, 8}) lights.push_back({'h', value});
        for (int value : {1, 2, 4, 8, 16, 32}) lights.push_back({'m', value});
        choose(0, turnedOn, 0, 0);
        return answer;
    }
};
