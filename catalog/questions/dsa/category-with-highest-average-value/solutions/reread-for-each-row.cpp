#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string categoryHighestAverage(vector<string>& categories, vector<int>& values) {
        string best = "";
        long long bestTotal = 0, bestCount = 0;
        for (const string& name : categories) {
            long long total = 0, count = 0;
            for (size_t j = 0; j < categories.size(); j++) {
                if (categories[j] == name) {
                    total += values[j];
                    count += 1;
                }
            }
            // total / count > bestTotal / bestCount, without dividing
            long long mine = total * bestCount;
            long long theirs = bestTotal * count;
            if (bestCount == 0 || mine > theirs) {
                best = name;
                bestTotal = total;
                bestCount = count;
            }
        }
        return best;
    }
};
