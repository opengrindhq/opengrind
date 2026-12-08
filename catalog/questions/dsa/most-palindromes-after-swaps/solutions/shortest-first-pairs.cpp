#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maxPalindromesAfterOperations(vector<string>& words) {
        vector<int> letters(26, 0);
        vector<int> lengths;
        for (const string& word : words) {
            lengths.push_back((int)word.size());
            for (char c : word) {
                letters[c - 'a']++;
            }
        }
        long long pairs = 0;
        for (int count : letters) {
            pairs += count / 2;
        }
        sort(lengths.begin(), lengths.end());
        int best = 0;
        for (int length : lengths) {
            if (length / 2 > pairs) {
                break;
            }
            pairs -= length / 2;
            best++;
        }
        return best;
    }
};
