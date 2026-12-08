#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> reportWords(string& text, int start, int end) {
        map<string, int> counts;
        int total = 0;
        string word;
        for (int i = start; i <= end; i++) {
            char c = i < end ? text[i] : ' ';
            if (c == ' ') {
                if (!word.empty()) {
                    counts[word]++;
                    total++;
                    word.clear();
                }
            } else {
                word += c;
            }
        }
        vector<string> out;
        out.push_back(to_string(total));
        for (auto& p : counts)
            if (p.second > 1) out.push_back(p.first);
        return out;
    }
};
