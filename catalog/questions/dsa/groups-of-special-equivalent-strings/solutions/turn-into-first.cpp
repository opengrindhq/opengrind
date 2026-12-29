#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int numSpecialEquivGroups(vector<string>& words) {
        vector<string> firsts;
        for (const string& word : words) {
            bool joined = false;
            for (const string& first : firsts) {
                if (canBecome(word, first)) {
                    joined = true;
                    break;
                }
            }
            if (!joined) {
                firsts.push_back(word);
            }
        }
        return (int)firsts.size();
    }

private:
    bool canBecome(const string& word, const string& goal) {
        string letters = word;
        int length = (int)letters.size();
        for (int i = 0; i < length; i++) {
            int j = i;
            while (j < length && letters[j] != goal[i]) {
                j += 2;
            }
            if (j >= length) {
                return false;
            }
            swap(letters[i], letters[j]);
        }
        return true;
    }
};
