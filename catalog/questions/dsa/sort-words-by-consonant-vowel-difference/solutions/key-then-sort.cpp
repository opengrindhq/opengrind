#include <algorithm>
#include <cstdlib>
#include <sstream>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> sortWords(string sentence) {
        vector<pair<int, string>> keyed;
        istringstream in(sentence);
        string word;
        while (in >> word) {
            int vowels = 0;
            for (char ch : word) {
                if (ch == 'a' || ch == 'e' || ch == 'i' || ch == 'o' || ch == 'u') vowels++;
            }
            keyed.push_back({abs((int)word.size() - 2 * vowels), word});
        }
        sort(keyed.begin(), keyed.end());
        vector<string> result;
        for (auto& p : keyed) result.push_back(p.second);
        return result;
    }
};
