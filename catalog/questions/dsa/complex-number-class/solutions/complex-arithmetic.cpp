#include <string>
using namespace std;

class ComplexNumber {
    long long real, imag;
public:
    ComplexNumber(int real, int imag) : real(real), imag(imag) {}
    void plus(int r, int i) { real += r; imag += i; }
    void multiply(int r, int i) {
        long long newReal = real * r - imag * i;
        long long newImag = real * i + imag * r;
        real = newReal;
        imag = newImag;
    }
    string print() { return to_string(real) + " + i" + to_string(imag); }
};
