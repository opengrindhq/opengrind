#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    string firstDuplicateWithin(vector<int>& ids, vector<int>& times) {
        unordered_map<int, int> last;  // ID -> the time of its latest use so far
        for (size_t i = 0; i < ids.size(); i++) {
            int x = ids[i], t = times[i];
            auto before = last.find(x);
            if (before != last.end()) {
                int gap = t - before->second;
                if (gap <= 10) {
                    return to_string(x);
                }
            }
            // Later transactions are closer to t than to any older use of x.
            last[x] = t;
        }
        return "NONE";
    }
};
