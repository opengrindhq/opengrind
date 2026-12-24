#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumLengthEncoding(vector<string>& words) {
        vector<string> unique;  // each word once, in the order given
        unordered_set<string> seen;
        for (const string& word : words) {
            if (seen.insert(word).second) {
                unique.push_back(word);
            }
        }
        int total = 0;
        for (size_t i = 0; i < unique.size(); i++) {
            const string& word = unique[i];
            bool inside = false;
            for (size_t j = 0; j < unique.size(); j++) {
                const string& other = unique[j];
                if (i != j && other.size() > word.size() &&
                    other.compare(other.size() - word.size(), word.size(), word) == 0) {
                    inside = true;
                    break;
                }
            }
            if (!inside) {
                int cost = (int)word.size() + 1;
                total += cost;
            }
        }
        return total;
    }
};
