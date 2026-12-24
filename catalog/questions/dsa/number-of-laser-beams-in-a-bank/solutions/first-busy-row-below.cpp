#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int numberOfBeams(vector<string>& bank) {
        vector<int> counts;
        for (const string& row : bank) {
            int devices = 0;
            for (char ch : row) {
                if (ch == '1') devices++;
            }
            counts.push_back(devices);
        }
        int total = 0;
        for (int i = 0; i < (int)counts.size(); i++) {
            int count = counts[i];
            if (count == 0) continue;
            // The first busy row below blocks every beam that would go past it.
            for (int j = i + 1; j < (int)counts.size(); j++) {
                if (counts[j] > 0) {
                    int beams = count * counts[j];
                    total += beams;
                    break;
                }
            }
        }
        return total;
    }
};
