#include <algorithm>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    string largestWordCount(vector<string>& messages, vector<string>& senders) {
        unordered_map<string, int> counts;
        for (size_t i = 0; i < messages.size(); i++) {
            int spaces = count(messages[i].begin(), messages[i].end(), ' ');
            counts[senders[i]] += spaces + 1;
        }
        string best;
        int best_count = -1;
        for (const auto& [name, words] : counts) {
            if (words > best_count || (words == best_count && name > best)) {
                best = name;
                best_count = words;
            }
        }
        return best;
    }
};
