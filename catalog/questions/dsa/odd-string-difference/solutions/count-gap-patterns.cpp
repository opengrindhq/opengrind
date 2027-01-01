#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
    // The gaps joined with commas, such as "1,1,": equal texts mean equal lists.
    string gapList(const string& word) {
        vector<int> places;
        for (char letter : word) places.push_back(letter - 'a');
        string key;
        for (size_t i = 0; i + 1 < places.size(); i++) {
            key += to_string(places[i + 1] - places[i]) + ",";
        }
        return key;
    }

public:
    string oddString(vector<string>& words) {
        vector<string> lists;
        unordered_map<string, int> counts;
        for (const string& word : words) {
            string gaps = gapList(word);
            lists.push_back(gaps);
            counts[gaps]++;
        }
        for (size_t i = 0; i < words.size(); i++) {
            int count = counts[lists[i]];
            if (count == 1) return words[i];
        }
        return "";
    }
};
