#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> divisibilityArray(string word, int m) {
        vector<int> result(word.size());
        long long remainder = 0;
        for (size_t i = 0; i < word.size(); i++) {
            remainder = (remainder * 10 + (word[i] - '0')) % m;
            result[i] = remainder == 0 ? 1 : 0;
        }
        return result;
    }
};
