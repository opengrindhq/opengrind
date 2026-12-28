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
            size_t start = 0;
            size_t pos = s.find(target, start);
            while (pos != string::npos) {
                count++;
                start = pos + 1;
                pos = s.find(target, start);
            }
            if (count > bestCount) {
                best = s;
                bestCount = count;
            }
        }
        return best;
    }
};
