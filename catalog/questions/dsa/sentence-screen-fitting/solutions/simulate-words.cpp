#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countSentenceFits(vector<string>& sentence, int rows, int cols) {
        int n = sentence.size();
        int copies = 0;
        int word = 0;
        for (int line = 0; line < rows; line++) {
            int room = cols;
            bool first = true;
            while (true) {
                const string& typed = sentence[word];
                // Every word on a line but the first needs a space before it.
                int space = first ? 0 : 1;
                int need = space + (int)typed.size();
                if (need > room) break;
                room -= need;
                first = false;
                if (word == n - 1) copies++;
                word = (word + 1) % n;
            }
        }
        return copies;
    }
};
