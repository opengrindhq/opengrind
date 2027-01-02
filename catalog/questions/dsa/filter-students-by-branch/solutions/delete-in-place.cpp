#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> filterBranch(vector<string>& records) {
        vector<string> kept = records;
        int i = 0;
        while (i < (int)kept.size()) {
            size_t first = kept[i].find(',');
            size_t second = kept[i].find(',', first + 1);
            string sid = kept[i].substr(0, first);
            string name = kept[i].substr(first + 1, second - first - 1);
            string branch = kept[i].substr(second + 1);
            if (branch == "Foundry") {
                kept[i] = "ID: " + sid + ", Name: " + name + ", Branch: " + branch;
                i++;
            } else {
                int moved = (int)kept.size() - i - 1;
                for (int j = i; j < i + moved; j++) {
                    kept[j] = move(kept[j + 1]);
                }
                kept.pop_back();
            }
        }
        if (kept.empty()) {
            kept.push_back("No students found in the Foundry branch.");
        }
        return kept;
    }
};
