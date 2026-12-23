#include <string>
#include <unordered_map>
using namespace std;

class Solution {
public:
    string frequencySort(string s) {
        string out;
        string left = s;
        while (!left.empty()) {
            // Recount what is left, then write every copy of the most frequent character.
            unordered_map<char, int> counts;
            for (char ch : left) {
                counts[ch]++;
            }
            char best = left[0];
            for (const auto& [ch, copies] : counts) {
                if (copies > counts.at(best)) {
                    best = ch;
                }
            }
            out.append(counts.at(best), best);
            string rest;
            for (char ch : left) {
                if (ch != best) {
                    rest.push_back(ch);
                }
            }
            left = rest;
        }
        return out;
    }
};
