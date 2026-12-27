#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> shortestUniquePrefix(vector<string>& words) {
        int n = words.size();
        vector<string> result;
        for (int i = 0; i < n; i++) {
            const string& word = words[i];
            vector<int> shared(n, 0);
            for (int j = 0; j < n; j++) {
                if (j != i) shared[j] = sharedLength(word, words[j]);
            }
            int longest = *max_element(shared.begin(), shared.end());
            result.push_back(word.substr(0, longest + 1));
        }
        return result;
    }

private:
    static int sharedLength(const string& a, const string& b) {
        int length = 0;
        while (length < (int)a.size() && length < (int)b.size() && a[length] == b[length]) length++;
        return length;
    }
};
