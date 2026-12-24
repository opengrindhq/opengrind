#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int shortestDistance(vector<string>& words, string word1, string word2) {
        vector<int> places1, places2;
        for (int i = 0; i < (int)words.size(); i++) {
            if (words[i] == word1) places1.push_back(i);
            if (words[i] == word2) places2.push_back(i);
        }
        int best = (int)words.size();
        for (int place1 : places1) {
            for (int place2 : places2) {
                int first = min(place1, place2), second = max(place1, place2);
                int gap = second - first;
                best = min(best, gap);
            }
        }
        return best;
    }
};
