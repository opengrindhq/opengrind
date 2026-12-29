#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int wordCount(vector<string>& startWords, vector<string>& targetWords) {
        unordered_set<int> starts;
        for (const string& word : startWords) {
            int mask = letterMask(word);
            starts.insert(mask);
        }
        int count = 0;
        for (const string& word : targetWords) {
            int mask = letterMask(word);
            for (char ch : word) {
                int bit = 1 << (ch - 'a');
                int rest = mask ^ bit;
                if (starts.count(rest)) {
                    count++;
                    break;
                }
            }
        }
        return count;
    }

private:
    int letterMask(const string& word) {
        int mask = 0;
        for (char ch : word) {
            mask |= 1 << (ch - 'a');
        }
        return mask;
    }
};
