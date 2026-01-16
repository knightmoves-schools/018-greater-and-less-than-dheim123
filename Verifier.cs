namespace knightmoves;
public class Verifier
{
    public string OldEnough(age){
        if (age > 17){
            return "old enough";
        }

        if (age == 17){
            return "";
        }
    }
    

    public string UnderAge(age){
        if (age < 18){
            return "under age";
        }

        if (age == 18){
            return "";
        }
    }


    public string LegalSpeed(speed){
        if (speed <= 50){
            return "legal speed";
        }

        if (speed >= 51){
            return "";
        }
    }


    public string IsGoldenYears(age){
        if (age >= 65){
            return "golden years";
        }

        if (age <= 64){
            return "";
        }
    }

    
}

