#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    bool hasGroupsSizeX(vector<int>& deck) {
        unordered_map<int, int> counts;
        for (int card : deck) {
            counts[card]++;
        }
        for (int size = 2; size <= (int)deck.size(); size++) {
            bool fits = true;
            for (const auto& entry : counts) {
                int left = entry.second % size;
                if (left > 0) {
                    fits = false;
                    break;
                }
            }
            if (fits) {
                return true;
            }
        }
        return false;
    }
};
