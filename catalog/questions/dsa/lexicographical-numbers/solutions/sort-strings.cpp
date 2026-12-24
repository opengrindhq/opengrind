#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> lexicalOrder(int n) {
        vector<string> texts;
        for (int number = 1; number <= n; number++) texts.push_back(to_string(number));
        sort(texts.begin(), texts.end());
        vector<int> out;
        for (const string& text : texts) out.push_back(stoi(text));
        return out;
    }
};
