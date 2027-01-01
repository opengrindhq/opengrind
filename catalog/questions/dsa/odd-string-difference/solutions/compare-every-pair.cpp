#include <string>
#include <vector>
using namespace std;

class Solution {
    // The gaps joined with commas, such as "1,1,": equal texts mean equal lists.
    string gapList(const string& word) {
        vector<int> places;
        for (char letter : word) places.push_back(letter - 'a');
        string gaps;
        for (size_t i = 0; i + 1 < places.size(); i++) {
            gaps += to_string(places[i + 1] - places[i]) + ",";
        }
        return gaps;
    }

public:
    string oddString(vector<string>& words) {
        int n = words.size();
        vector<string> lists;
        for (const string& word : words) lists.push_back(gapList(word));
        for (int i = 0; i < n; i++) {
            vector<int> twins;  // the other words with the same gap list as words[i]
            for (int j = 0; j < n; j++) {
                if (j != i && lists[j] == lists[i]) twins.push_back(j);
            }
            if (twins.empty()) return words[i];
        }
        return "";
    }
};
