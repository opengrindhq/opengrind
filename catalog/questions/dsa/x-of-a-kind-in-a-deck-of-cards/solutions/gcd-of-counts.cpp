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
        // Fold the counts into their greatest common divisor, the biggest size that divides them all.
        int g = 0;
        for (const auto& entry : counts) {
            int a = g, b = entry.second;
            while (b > 0) {
                int left = a % b;
                a = b;
                b = left;
            }
            g = a;
        }
        return g >= 2;
    }
};
