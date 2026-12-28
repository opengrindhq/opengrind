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
            int words = spaces + 1;  // one space between each word and the next
            counts[senders[i]] += words;
        }

        string best;
        int bestCount = 0;
        for (const auto& [name, total] : counts) {
            if (total > bestCount || (total == bestCount && name > best)) {
                best = name;
                bestCount = total;
            }
        }
        return best;
    }
};
