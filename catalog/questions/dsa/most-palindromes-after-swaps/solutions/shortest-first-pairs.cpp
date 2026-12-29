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
            int made = count / 2;
            pairs += made;
        }
        sort(lengths.begin(), lengths.end());
        long long left = pairs;
        int best = 0;
        for (int length : lengths) {
            int need = length / 2;  // the middle letter of an odd length needs no partner
            if (need > left) {
                break;  // every later word needs at least as many
            }
            left -= need;
            best++;
        }
        return best;
    }
};
