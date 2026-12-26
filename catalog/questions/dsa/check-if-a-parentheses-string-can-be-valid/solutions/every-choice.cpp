#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool canBeValid(string s, string locked) {
        unordered_set<int> reachable = {0};  // the open counts some choice can leave
        for (size_t i = 0; i < s.size(); i++) {
            vector<int> steps;
            if (locked[i] == '1') steps = {s[i] == '(' ? 1 : -1};
            else steps = {1, -1};
            unordered_set<int> next;
            for (int b : reachable)
                for (int d : steps)
                    if (b + d >= 0) next.insert(b + d);
            reachable = next;
            if (reachable.empty()) return false;
        }
        return reachable.count(0) > 0;
    }
};
