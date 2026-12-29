#include <string>
#include <vector>
using namespace std;

class Solution {
    // One bit for each letter the word uses: a is bit 0, z is bit 25.
    int lettersOf(const string& word) {
        int letters = 0;
        for (char c : word) {
            letters |= 1 << (c - 'a');
        }
        return letters;
    }

public:
    int similarPairs(vector<string>& words) {
        int n = words.size();
        int pairs = 0;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int left = lettersOf(words[i]);
                int right = lettersOf(words[j]);
                if (left == right) {
                    pairs++;
                }
            }
        }
        return pairs;
    }
};
