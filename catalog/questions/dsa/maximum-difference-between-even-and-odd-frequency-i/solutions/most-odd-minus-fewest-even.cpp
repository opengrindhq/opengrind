#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDifference(string s) {
        vector<int> counts(26, 0);
        for (char letter : s) counts[letter - 'a']++;
        int mostOdd = 0;  // 0 means none kept yet
        int fewestEven = 0;
        for (int count : counts) {
            if (count == 0) continue;  // this letter isn't in s
            if (count % 2 == 1) {
                if (count > mostOdd) mostOdd = count;
            } else if (fewestEven == 0 || count < fewestEven) {
                fewestEven = count;
            }
        }
        return mostOdd - fewestEven;
    }
};
