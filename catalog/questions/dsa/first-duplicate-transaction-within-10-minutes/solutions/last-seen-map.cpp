#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    string firstDuplicateWithin(vector<int>& ids, vector<int>& times) {
        unordered_map<int, int> last;
        for (size_t i = 0; i < ids.size(); i++) {
            auto it = last.find(ids[i]);
            if (it != last.end() && times[i] - it->second <= 10) {
                return to_string(ids[i]);
            }
            last[ids[i]] = times[i];
        }
        return "NONE";
    }
};
