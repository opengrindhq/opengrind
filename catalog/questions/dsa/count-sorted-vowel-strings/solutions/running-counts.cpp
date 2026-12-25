#include <vector>
using namespace std;

class Solution {
public:
    int countVowelStrings(int n) {
        vector<int> counts(5, 1);
        for (int length = 2; length <= n; length++) {
            int total = 0;
            for (int v = 0; v < 5; v++) {
                int same = counts[v];  // read before it is written over
                total += same;
                counts[v] = total;
            }
        }
        int answer = 0;
        for (int c : counts) answer += c;
        return answer;
    }
};
