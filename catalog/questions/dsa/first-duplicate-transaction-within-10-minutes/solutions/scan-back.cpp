#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string firstDuplicateWithin(vector<int>& ids, vector<int>& times) {
        for (size_t j = 0; j < ids.size(); j++) {
            for (size_t i = 0; i < j; i++) {
                int gap = times[j] - times[i];
                bool repeat = ids[i] == ids[j] && gap <= 10;
                if (repeat) {
                    return to_string(ids[j]);
                }
            }
        }
        return "NONE";
    }
};
