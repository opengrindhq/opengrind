#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool haveConflict(vector<string>& event1, vector<string>& event2) {
        auto minutes = [](const string& t) { return stoi(t.substr(0, 2)) * 60 + stoi(t.substr(3, 2)); };
        int start1 = minutes(event1[0]), end1 = minutes(event1[1]);
        int start2 = minutes(event2[0]), end2 = minutes(event2[1]);
        // Both checks are needed: each event must start no later than the other one ends.
        return start1 <= end2 && start2 <= end1;
    }
};
