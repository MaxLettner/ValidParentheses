namespace ValidParentheses;

class Program
{
    static void Main(string[] args)
    {
        static bool IsValid(string s) {
            int roundPar = 0, edgePar = 0, swingPar = 0;
            char[] charS = s.ToCharArray();

            for(int i = 0;i < charS.Length;i++) {
                switch(i) {
                    case '(': roundPar++;break;
                    case ')': roundPar--;break;
                    case '[': edgePar++;break;
                    case ']': edgePar--;break;
                    case '{': swingPar++;break;
                    case '}': swingPar--;break;
                }
            }
            return roundPar==0&&edgePar==0&&swingPar==0;
        
        }
    }
}