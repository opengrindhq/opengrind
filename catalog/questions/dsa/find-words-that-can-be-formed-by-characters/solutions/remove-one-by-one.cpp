#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countCharacters(vector<string>& words, string chars) {
        int total = 0;
        for (const string& word : words) {
            string pool = chars; // every word starts with all the letters again
            bool spelled = true;
            for (char letter : word) {
                size_t place = pool.find(letter);
                if (place != string::npos) {
                    pool.erase(place, 1); // used: it can't serve this word twice
                } else {
                    spelled = false; // no copy of this letter is left
                    break;
                }
            }
            if (spelled) total += (int)word.size();
        }
        return total;
    }
};
