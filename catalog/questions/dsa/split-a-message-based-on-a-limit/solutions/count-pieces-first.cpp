#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> splitMessage(string message, int limit) {
        int total = message.size();
        int digitSum = 0;  // digits in the piece numbers 1 to k - 1
        for (int k = 1; k <= total; k++) {
            if (k > 1) digitSum += to_string(k - 1).size();
            int widthK = to_string(k).size();
            // Piece i carries the tag "<i/k>", which is 3 + digits(i) + digits(k) characters.
            // Pieces 1 to k - 1 are exactly full, so the widest tag, piece k - 1's, must leave room for a letter.
            if (k > 1 && limit - 3 - widthK - (int)to_string(k - 1).size() < 1) continue;
            int fullLetters = (k - 1) * (limit - 3 - widthK) - digitSum;
            int lastRoom = limit - 3 - 2 * widthK;
            int capacity = fullLetters + lastRoom;
            // The last piece must get at least one letter, and no more than it has room for.
            if (fullLetters < total && total <= capacity) {
                vector<string> pieces;
                int start = 0;
                for (int i = 1; i < k; i++) {
                    int size = limit - 3 - widthK - (int)to_string(i).size();
                    string letters = message.substr(start, size);
                    pieces.push_back(letters + "<" + to_string(i) + "/" + to_string(k) + ">");
                    start += size;
                }
                pieces.push_back(message.substr(start) + "<" + to_string(k) + "/" + to_string(k) + ">");
                return pieces;
            }
        }
        return {};
    }
};
