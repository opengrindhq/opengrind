#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> commonChars(vector<string>& words) {
        vector<int> least(26, 0);
        for (char ch : words[0]) least[ch - 'a']++;
        for (size_t w = 1; w < words.size(); w++) {
            vector<int> here(26, 0);
            for (char ch : words[w]) here[ch - 'a']++;
            for (int i = 0; i < 26; i++) least[i] = min(least[i], here[i]);
        }
        vector<string> answer;
        for (int i = 0; i < 26; i++) {
            for (int t = 0; t < least[i]; t++) answer.push_back(string(1, (char)('a' + i)));
        }
        return answer;
    }
};
