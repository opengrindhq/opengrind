#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int numSimilarGroups(vector<string>& strs) {
        // From each unvisited word, walk to every word one swap away that is in the list, and mark them all.
        unordered_set<string> words(strs.begin(), strs.end());
        unordered_set<string> seen;
        int groups = 0;
        for (const string& start : strs) {
            if (seen.count(start)) continue;
            groups++;
            seen.insert(start);
            vector<string> stack = {start};
            while (!stack.empty()) {
                string word = stack.back();
                stack.pop_back();
                vector<string> found;  // the new friends this word leads to
                string letters = word;
                for (size_t i = 0; i < letters.size(); i++) {
                    for (size_t j = i + 1; j < letters.size(); j++) {
                        swap(letters[i], letters[j]);
                        if (words.count(letters) && !seen.count(letters)) {
                            seen.insert(letters);
                            found.push_back(letters);
                        }
                        swap(letters[i], letters[j]);
                    }
                }
                stack.insert(stack.end(), found.begin(), found.end());
            }
        }
        return groups;
    }
};
