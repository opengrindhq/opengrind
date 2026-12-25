#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> commonChars(vector<string>& words) {
        vector<string> rest(words.begin() + 1, words.end());  // the copies still unused in every other word
        vector<string> answer;
        for (char letter : words[0]) {
            vector<size_t> places;
            for (const string& word : rest) {
                size_t place = word.find(letter);
                if (place == string::npos) break;
                places.push_back(place);
            }
            if (places.size() == rest.size()) {
                for (size_t w = 0; w < rest.size(); w++) rest[w].erase(places[w], 1);  // each copy pairs up only once
                answer.push_back(string(1, letter));
            }
        }
        return answer;
    }
};
