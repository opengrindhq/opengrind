#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool haveConflict(vector<string>& event1, vector<string>& event2) {
        auto minutes = [](const string& time) {
            int hour = stoi(time.substr(0, 2)), minute = stoi(time.substr(3, 2));
            int count = hour * 60 + minute;
            return count;
        };
        int start1 = minutes(event1[0]), end1 = minutes(event1[1]);
        int start2 = minutes(event2[0]), end2 = minutes(event2[1]);
        // The second event may lie wholly before the first, or wholly after it. Meeting at one moment is a clash, so equal times pass.
        bool notBefore = start1 <= end2;
        bool notAfter = start2 <= end1;
        return notBefore && notAfter;
    }
};
