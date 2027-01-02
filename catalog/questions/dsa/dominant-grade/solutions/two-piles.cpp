#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    char dominantGrade(string grades) {
        vector<char> high, low;
        for (char g : grades) {
            if (g <= 'C') {
                high.push_back(g);
            } else {
                low.push_back(g);
            }
        }
        if (high.size() > low.size()) return *min_element(high.begin(), high.end());
        if (low.size() > high.size()) return *min_element(low.begin(), low.end());
        return *min_element(grades.begin(), grades.end());
    }
};
