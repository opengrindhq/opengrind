#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string maxOccurrences(vector<string>& arr, string target) {
        string best = arr[0];
        int bestCount = -1;
        for (const string& s : arr) {
            int count = 0;
            size_t pos = s.find(target);
            while (pos != string::npos) {
                count++;
                pos = s.find(target, pos + 1);
            }
            if (count > bestCount) {
                best = s;
                bestCount = count;
            }
        }
        return best;
    }
};
