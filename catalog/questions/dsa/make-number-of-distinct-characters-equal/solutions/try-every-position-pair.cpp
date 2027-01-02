#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    bool isItPossible(string word1, string word2) {
        for (size_t i = 0; i < word1.size(); i++) {
            for (size_t j = 0; j < word2.size(); j++) {
                string swapped1 = word1;
                string swapped2 = word2;
                swapped1[i] = word2[j];
                swapped2[j] = word1[i];
                int new1 = (int)unordered_set<char>(swapped1.begin(), swapped1.end()).size();
                int new2 = (int)unordered_set<char>(swapped2.begin(), swapped2.end()).size();
                if (new1 == new2) return true;
            }
        }
        return false;
    }
};
