#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int uniqueLetterString(string s) {
        int n = s.size();
        long long total = 0;
        for (int i = 0; i < n; i++) {
            vector<int> counts(26, 0);
            int unique = 0;
            for (int j = i; j < n; j++) {
                int c = s[j] - 'A';
                counts[c]++;
                if (counts[c] == 1) unique++;
                else if (counts[c] == 2) unique--;
                total += unique;
            }
        }
        return (int)total;
    }
};
